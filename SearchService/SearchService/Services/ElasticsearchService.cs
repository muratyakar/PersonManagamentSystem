using Nest;
using SearchService.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace SearchService.Services
{
    public class ElasticsearchService : IElasticsearchService
    {
        private readonly IElasticClient _elasticClient;
        private readonly ILogger<ElasticsearchService> _logger;
        private const string LeavesIndexName = "leaves";
        private const string PersonsIndexName = "persons";

        public ElasticsearchService(IConfiguration configuration, ILogger<ElasticsearchService> logger)
        {
            _logger = logger;
            
            var settings = new ConnectionSettings(new Uri(configuration["Elasticsearch:Url"] ?? "http://localhost:9200"))
                .DefaultIndex(LeavesIndexName)
                .EnableDebugMode()
                .PrettyJson()
                .EnableApiVersioningHeader(); // ES 8.x ile NEST 7.x uyumluluğu

            _elasticClient = new ElasticClient(settings);
        }

        public async Task<bool> IndexLeaveAsync(LeaveSearchModel leave)
        {
            try
            {
                var response = await _elasticClient.IndexAsync(leave, i => i.Index(LeavesIndexName).Id(leave.Id));
                
                if (response.IsValid)
                {
                    _logger.LogInformation("Leave indexed successfully: {Id}", leave.Id);
                    return true;
                }
                else
                {
                    _logger.LogError("Failed to index leave: {Error}", response.OriginalException?.Message);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error indexing leave: {Id}", leave.Id);
                return false;
            }
        }

        public async Task<bool> UpdateLeaveAsync(LeaveSearchModel leave)
        {
            try
            {
                var response = await _elasticClient.UpdateAsync<LeaveSearchModel>(leave.Id, u => u
                    .Index(LeavesIndexName)
                    .Doc(leave)
                    .DocAsUpsert());

                if (response.IsValid)
                {
                    _logger.LogInformation("Leave updated successfully: {Id}", leave.Id);
                    return true;
                }
                else
                {
                    _logger.LogError("Failed to update leave: {Error}", response.OriginalException?.Message);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating leave: {Id}", leave.Id);
                return false;
            }
        }

        public async Task<bool> DeleteLeaveAsync(string id)
        {
            try
            {
                var response = await _elasticClient.DeleteAsync<LeaveSearchModel>(id, d => d.Index(LeavesIndexName));
                return response.IsValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting leave with id {Id}", id);
                return false;
            }
        }

        public async Task<LeaveSearchResponse<LeaveSearchModel>> SearchLeavesAsync(LeaveSearchRequest request)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            
            try
            {
                // Güvenli sıralama alanı seçimi
                var sortField = (request.SortBy ?? "izinBasZamani").ToLower();
                sortField = sortField switch
                {
                    "izinbaszamani" => "izinBasZamani",
                    "personelind" => "personelInd",
                    "izintipi" => "izinTipi",
                    "kayt" => "kayT",
                    _ => "izinBasZamani"
                };

                var response = await _elasticClient.SearchAsync<LeaveSearchModel>(s => s
                    .Index(LeavesIndexName)
                    .From((request.Page - 1) * request.PageSize)
                    .Size(request.PageSize)
                    .Query(q => q
                        .Bool(b => b
                            .Must(m => m
                                .Term(t => t.Field("deleted").Value(false))
                            )
                            .Filter(f => request.PersonelId.HasValue
                                ? f.Term(t => t.Field("personelInd").Value(request.PersonelId.Value))
                                : null)
                            .Filter(f => request.IzinTipi.HasValue
                                ? f.Term(t => t.Field("izinTipi").Value(request.IzinTipi.Value))
                                : null)
                            .Filter(f => !string.IsNullOrEmpty(request.DataSource) && request.DataSource != "all"
                                ? f.Term(t => t.Field("dataSource").Value(request.DataSource))
                                : null)
                            .Filter(f => (request.StartDate.HasValue || request.EndDate.HasValue)
                                ? f.DateRange(dr => dr.Field("izinBasZamani")
                                    .GreaterThanOrEquals(request.StartDate)
                                    .LessThanOrEquals(request.EndDate))
                                : null)
                        )
                    )
                    .Sort(sort => sort.Field(f => f
                        .Field(sortField)
                        .UnmappedType(sortField == "izinBasZamani" ? FieldType.Date : FieldType.Keyword)
                        .Order(request.SortOrder?.ToLower() == "asc" ? SortOrder.Ascending : SortOrder.Descending)))
                );

                stopwatch.Stop();

                if (response.IsValid)
                {
                    var result = new LeaveSearchResponse<LeaveSearchModel>
                    {
                        Data = response.Documents.ToList(),
                        TotalCount = (int)response.Total,
                        Page = request.Page,
                        PageSize = request.PageSize,
                        TotalPages = (int)Math.Ceiling((double)response.Total / request.PageSize),
                        HasNextPage = request.Page < Math.Ceiling((double)response.Total / request.PageSize),
                        HasPreviousPage = request.Page > 1,
                        SearchTimeMs = stopwatch.ElapsedMilliseconds
                    };

                    _logger.LogInformation("Leave search completed in {Time}ms, found {Count} results", 
                        stopwatch.ElapsedMilliseconds, response.Total);

                    return result;
                }
                else
                {
                    _logger.LogError("Leave search failed: {Error}", response.OriginalException?.Message);
                    return new LeaveSearchResponse<LeaveSearchModel>();
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error during leave search");
                return new LeaveSearchResponse<LeaveSearchModel>();
            }
        }

        // Person arama metodları
        public async Task<PersonSearchResponse<PersonSearchModel>> SearchPersonsAsync(PersonSearchRequest request)
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            try
            {
                var sortField = (request.SortBy ?? "kayitTarihi").ToLower();
                sortField = sortField switch
                {
                    "kayittarihi" => "kayitTarihi",
                    "ad" => "ad",
                    "soyad" => "soyad",
                    "tckno" => "tckno",
                    _ => "kayitTarihi"
                };

                var response = await _elasticClient.SearchAsync<PersonSearchModel>(s => s
                    .Index(PersonsIndexName)
                    .From((request.Page - 1) * request.PageSize)
                    .Size(request.PageSize)
                    .Query(q => q
                        .Bool(b => b
                            .Must(m => !string.IsNullOrEmpty(request.Query)
                                ? m.MultiMatch(mm => mm
                                    .Query(request.Query)
                                    .Fields(new Field[] { "ad^2", "soyad^2", "eposta", "adres" })
                                )
                                : null)
                            .Filter(f => f.Term(t => t.Field("deleted").Value(false)))
                            .Filter(f => !string.IsNullOrEmpty(request.TCKNO) ? f.Term(t => t.Field("tckno").Value(request.TCKNO)) : null)
                            .Filter(f => !string.IsNullOrEmpty(request.SicilNo) ? f.Term(t => t.Field("sicilNo").Value(request.SicilNo)) : null)
                            .Filter(f => !string.IsNullOrEmpty(request.Eposta) ? f.Term(t => t.Field("eposta").Value(request.Eposta)) : null)
                            .Filter(f => !string.IsNullOrEmpty(request.Cinsiyet) ? f.Term(t => t.Field("cinsiyet").Value(request.Cinsiyet)) : null)
                            .Filter(f => !string.IsNullOrEmpty(request.Uyrugu) ? f.Term(t => t.Field("uyrugu").Value(request.Uyrugu)) : null)
                            .Filter(f => !string.IsNullOrEmpty(request.MedeniDurumu) ? f.Term(t => t.Field("medeniDurumu").Value(request.MedeniDurumu)) : null)
                            .Filter(f => !string.IsNullOrEmpty(request.CalismaTipi) ? f.Term(t => t.Field("calismaTipi").Value(request.CalismaTipi)) : null)
                            .Filter(f => !string.IsNullOrEmpty(request.SozlesmeTipi) ? f.Term(t => t.Field("sozlesmeTipi").Value(request.SozlesmeTipi)) : null)
                            .Filter(f => !string.IsNullOrEmpty(request.DataSource) && request.DataSource != "all"
                                ? f.Term(t => t.Field("dataSource").Value(request.DataSource))
                                : null)
                            .Filter(f => (request.StartDate.HasValue || request.EndDate.HasValue)
                                ? f.DateRange(dr => dr.Field("kayitTarihi")
                                    .GreaterThanOrEquals(request.StartDate)
                                    .LessThanOrEquals(request.EndDate))
                                : null)
                        )
                    )
                    .Sort(sort => sort.Field(f => f
                        .Field(sortField)
                        .UnmappedType(sortField == "kayitTarihi" ? FieldType.Date : FieldType.Keyword)
                        .Order(request.SortOrder?.ToLower() == "asc" ? SortOrder.Ascending : SortOrder.Descending)))
                );

                stopwatch.Stop();

                if (response.IsValid)
                {
                    var result = new PersonSearchResponse<PersonSearchModel>
                    {
                        Data = response.Documents.ToList(),
                        TotalCount = (int)response.Total,
                        Page = request.Page,
                        PageSize = request.PageSize,
                        TotalPages = (int)Math.Ceiling((double)response.Total / request.PageSize),
                        HasNextPage = request.Page < Math.Ceiling((double)response.Total / request.PageSize),
                        HasPreviousPage = request.Page > 1,
                        SearchTimeMs = stopwatch.ElapsedMilliseconds
                    };
                    _logger.LogInformation("Person search completed in {Time}ms, found {Count} results",
                        stopwatch.ElapsedMilliseconds, response.Total);
                    return result;
                }
                else
                {
                    _logger.LogError("Person search failed: {Error}", response.OriginalException?.Message);
                    return new PersonSearchResponse<PersonSearchModel>();
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.LogError(ex, "Error during person search");
                return new PersonSearchResponse<PersonSearchModel>();
            }
        }

        public async Task<bool> IndexPersonAsync(PersonSearchModel person)
        {
            try
            {
                var response = await _elasticClient.IndexAsync(person, i => i.Index(PersonsIndexName).Id(person.Id));
                return response.IsValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error indexing person with id {Id}", person.Id);
                return false;
            }
        }

        public async Task<bool> UpdatePersonAsync(PersonSearchModel person)
        {
            try
            {
                var response = await _elasticClient.UpdateAsync<PersonSearchModel>(person.Id, u => u.Index(PersonsIndexName).Doc(person));
                return response.IsValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating person with id {Id}", person.Id);
                return false;
            }
        }

        public async Task<bool> DeletePersonAsync(string id)
        {
            try
            {
                var response = await _elasticClient.DeleteAsync<PersonSearchModel>(id, d => d.Index(PersonsIndexName));
                return response.IsValid;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting person with id {Id}", id);
                return false;
            }
        }

        public async Task<bool> CreateIndexAsync()
        {
            try
            {
                // Leaves index
                var leavesExists = await _elasticClient.Indices.ExistsAsync(LeavesIndexName);
                if (!leavesExists.Exists)
                {
                    var createLeaves = await _elasticClient.Indices.CreateAsync(LeavesIndexName, c => c
                        .Map<LeaveSearchModel>(m => m
                            .Properties(p => p
                                .Text(t => t.Name(n => n.IzinAdresi).Analyzer("standard"))
                                .Text(t => t.Name(n => n.DigerAciklama).Analyzer("standard"))
                                .Text(t => t.Name(n => n.OnayMetni).Analyzer("standard"))
                                .Keyword(k => k.Name(n => n.DataSource))
                                .Keyword(k => k.Name(n => n.Id))
                                .Number(n => n.Name(n => n.PersonelInd).Type(NumberType.Integer))
                                .Number(n => n.Name(n => n.IzinTipi).Type(NumberType.Integer))
                                .Date(d => d.Name(n => n.IzinBasZamani))
                                .Date(d => d.Name(n => n.IzinBitZamani))
                                .Date(d => d.Name(n => n.KayT))
                                .Boolean(b => b.Name(n => n.Deleted))
                            )
                        )
                    );
                    if (!createLeaves.IsValid)
                    {
                        _logger.LogError("Failed to create leaves index: {Error}", createLeaves.OriginalException?.Message);
                        return false;
                    }
                }

                // Persons index
                var personsExists = await _elasticClient.Indices.ExistsAsync(PersonsIndexName);
                if (!personsExists.Exists)
                {
                    var createPersons = await _elasticClient.Indices.CreateAsync(PersonsIndexName, c => c
                        .Map<PersonSearchModel>(m => m
                            .Properties(p => p
                                .Text(t => t.Name(n => n.Ad).Analyzer("standard"))
                                .Text(t => t.Name(n => n.Soyad).Analyzer("standard"))
                                .Text(t => t.Name(n => n.Adres).Analyzer("standard"))
                                .Keyword(k => k.Name(n => n.TCKNO))
                                .Keyword(k => k.Name(n => n.SicilNo))
                                .Keyword(k => k.Name(n => n.Eposta))
                                .Keyword(k => k.Name(n => n.Cinsiyet))
                                .Keyword(k => k.Name(n => n.Uyrugu))
                                .Keyword(k => k.Name(n => n.MedeniDurumu))
                                .Keyword(k => k.Name(n => n.CalismaTipi))
                                .Keyword(k => k.Name(n => n.SozlesmeTipi))
                                .Keyword(k => k.Name(n => n.DataSource))
                                .Keyword(k => k.Name(n => n.Id))
                                .Date(d => d.Name(n => n.KayitTarihi))
                                .Boolean(b => b.Name(n => n.Deleted))
                            )
                        )
                    );
                    if (!createPersons.IsValid)
                    {
                        _logger.LogError("Failed to create persons index: {Error}", createPersons.OriginalException?.Message);
                        return false;
                    }
                }

                _logger.LogInformation("Indices ensured (leaves, persons)");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating indices");
                return false;
            }
        }

        public async Task<bool> DeleteIndexAsync()
        {
            try
            {
                var delLeaves = await _elasticClient.Indices.DeleteAsync(LeavesIndexName);
                var delPersons = await _elasticClient.Indices.DeleteAsync(PersonsIndexName);
                var ok = delLeaves.IsValid && delPersons.IsValid;
                if (ok)
                {
                    _logger.LogInformation("Indices {LeavesIndexName} and {PersonsIndexName} deleted successfully", LeavesIndexName, PersonsIndexName);
                }
                else
                {
                    _logger.LogError("Failed to delete indices: leaves ok={LeavesOk}, persons ok={PersonsOk}", delLeaves.IsValid, delPersons.IsValid);
                }
                return ok;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting indices");
                return false;
            }
        }

        public async Task<long> GetTotalCountAsync()
        {
            try
            {
                var response = await _elasticClient.CountAsync<LeaveSearchModel>(c => c
                    .Index(LeavesIndexName)
                    .Query(q => q.Term(t => t.Field(f => f.Deleted).Value(false)))
                );

                if (response.IsValid)
                {
                    return response.Count;
                }
                else
                {
                    _logger.LogError("Failed to get total count: {Error}", response.OriginalException?.Message);
                    return 0;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting total count");
                return 0;
            }
        }
    }
}

