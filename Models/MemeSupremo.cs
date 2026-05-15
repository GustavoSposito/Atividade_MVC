using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Atividade_MVC.Models
{
    [Table("MEMES_SUPREMOS")]
    public class MemeSupremo
    {
        [Key]
        [Column("id_meme")]
        public int Id { get; set; }

        [Required]
        [Column("nome_da_lenda")]
        public string Nome { get; set; }

        [Column("poder_de_luta")]
        public decimal Poder { get; set; }

        [Column("data_do_auge")]
        public DateTime DataAuge { get; set; }

        [Column("tier_de_respeito")]
        public string Tier { get; set; }
    }
}