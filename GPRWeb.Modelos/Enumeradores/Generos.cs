using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GPRWeb.Modelos.Enumeradores
{
    public enum Generos
    {
        [StringValue("Action")]
        Action = 28,
        [StringValue("Adventure")]
        Adventure = 12,
        [StringValue("Animation")]
        Animation = 16,
        [StringValue("Comedy")]
        Comedy = 35,
        [StringValue("Crime")]
        Crime = 80,
        [StringValue("Documentary")]
        Documentary = 99,
        [StringValue("Drama")]
        Drama = 18,
        [StringValue("Family")]
        Family = 10751,
        [StringValue("Fantasy")]
        Fantasy = 14,
        [StringValue("History")]
        History = 36,
        [StringValue("Horror")]
        Horror = 27,
        [StringValue("Music")]
        Music = 10402,
        [StringValue("Mystery")]
        Mystery = 9648,
        [StringValue("Romance")]
        Romance = 10749,
        [StringValue("Science Fiction")]
        ScienceFiction = 878,
        [StringValue("TV Movie")]
        TVMovie = 10770,
        [StringValue("Thriller")]
        Thriller = 53,
        [StringValue("War")]
        War = 10752,
        [StringValue("Western")]
        Western = 37
    }

}
