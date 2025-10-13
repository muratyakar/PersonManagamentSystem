using System.ComponentModel.DataAnnotations;

namespace LeaveService.Entities
{
    public enum LeaveTypeEnum
    {
        [Display(Name = "Yıllık İzin")]
        YillikIzin = 1,

        [Display(Name = "Ücretsiz İzin")]
        UcretsizIzin = 2,

        [Display(Name = "Ücretli İzin")]
        UcretliIzin = 3,

        [Display(Name = "Doğum İzni")]
        DogumIzni = 4,

        [Display(Name = "Babalık İzni")]
        BabalikIzni = 5,

        [Display(Name = "Evlenme İzni")]
        EvlenmeIzni = 6,

        [Display(Name = "Ölüm İzni")]
        OlumIzni = 7,

        [Display(Name = "Hastalık İzni")]
        HastalikIzni = 8
    }
}

