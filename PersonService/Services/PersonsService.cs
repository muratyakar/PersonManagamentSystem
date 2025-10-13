using Microsoft.EntityFrameworkCore;
using PersonService.Data;
using PersonService.Entities;
using PersonService.Services.Abstract;
using PersonService.Events;
using System.Reflection.Metadata.Ecma335;

namespace PersonService.Services
{
    public class PersonsService : IPersonService
    {
        private readonly PersonDbContext _context;
        private readonly IRabbitMQPublisherService _rabbitMQPublisherService;

        public PersonsService(PersonDbContext context, IRabbitMQPublisherService rabbitMQPublisherService)
        {
            _context = context;
            _rabbitMQPublisherService = rabbitMQPublisherService;
        }

        public async Task<Persons> CreateAsync(Persons request)
        {
            var person = new Persons
            {
                Ad = request.Ad,
                Soyad = request.Soyad,
                DogumTarihi = request.DogumTarihi,
                TCKNO = request.TCKNO,
                Cinsiyet = request.Cinsiyet,
                TelefonCep = request.TelefonCep,
                Eposta = request.Eposta,
                Adres = request.Adres,
                SehirId = request.SehirId,
            };

            _context.Personels.Add(person);
            await _context.SaveChangesAsync();

            
            var personCreatedEvent = new PersonCreatedEvent(
                person.Id,
                person.Ad,
                person.Soyad,
                person.Eposta,
                person.TelefonCep
            );
            _rabbitMQPublisherService.PublishPersonCreatedEvent(personCreatedEvent);

            return person;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var person = await _context.Personels.FindAsync(id);
            if (person == null) return false;

            
            var personDeletedEvent = new PersonDeletedEvent(
                person.Id,
                person.Ad,
                person.Soyad
            );
            _rabbitMQPublisherService.PublishPersonDeletedEvent(personDeletedEvent);

            _context.Personels.Remove(person);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<Persons>> GetAllAsync()
        {
            var persons = await _context.Personels.ToListAsync();

            return persons.Select(p => new Persons
            {
                Id = p.Id,
                Ad = p.Ad,
                Soyad = p.Soyad,
                DogumTarihi = p.DogumTarihi,
                Cinsiyet = p.Cinsiyet,
                TelefonCep = p.TelefonCep,
                Eposta = p.Eposta,
                Adres = p.Adres,
                SehirId = p.SehirId
            }).ToList();
        }

        public async Task<Persons?> GetByIdAsync(int id)
        {
            var person = await _context.Personels.FindAsync(id);
            if (person == null) return null;

            return new Persons
            {
                Id = person.Id,
                Ad = person.Ad,
                Soyad = person.Soyad,
                DogumTarihi = person.DogumTarihi,
                Cinsiyet = person.Cinsiyet,
                TelefonCep = person.TelefonCep,
                Eposta = person.Eposta,
                Adres = person.Adres,
                SehirId = person.SehirId
            };
        }

        public async Task<Persons?> UpdateAsync(Persons persons,int id)
        {
            var person = await _context.Personels.FindAsync(id);
            if (person == null) return null;

            person.Ad = persons.Ad;
            person.Soyad = persons.Soyad;
            person.DogumTarihi = persons.DogumTarihi;
            person.Cinsiyet = persons.Cinsiyet;
            person.TelefonCep = persons.TelefonCep;
            person.Eposta = persons.Eposta;
            person.Adres = persons.Adres;
            person.SehirId = persons.SehirId;

            await _context.SaveChangesAsync();

           
            var changedProperties = new Dictionary<string, object>
            {
                { "Ad", person.Ad },
                { "Soyad", person.Soyad },
                { "Eposta", person.Eposta },
                { "TelefonCep", person.TelefonCep }
            };

            var personUpdatedEvent = new PersonUpdatedEvent(
                person.Id,
                person.Ad,
                person.Soyad,
                person.Eposta,
                person.TelefonCep,
                changedProperties
            );
            _rabbitMQPublisherService.PublishPersonUpdatedEvent(personUpdatedEvent);

            return new Persons
            {
                Id = person.Id,
                Ad = person.Ad,
                Soyad = person.Soyad,
                DogumTarihi = person.DogumTarihi,
                Cinsiyet = person.Cinsiyet,
                TelefonCep = person.TelefonCep,
                Eposta = person.Eposta,
                Adres = person.Adres,
                SehirId = person.SehirId
            };
        }
    }
}
