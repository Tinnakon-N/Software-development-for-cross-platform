using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductApi.Models
{
    [Table("User")]
    public class USER
    {
        [Key]
        // 💡 บรรทัดนี้สำคัญมาก! เป็นการบอก EF Core ว่าไม่ต้องส่งฟิลด์นี้ไปตอน INSERT ข้อมูล เพราะฐานข้อมูลจะเจนเลขให้เอง
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("user_id")]
        public int UserId { get; set; }

        [Column("full_name")]
        public string? FullName { get; set; }

        [Column("gmail")]
        public string? Gmail { get; set; }

        [Column("password")]
        public string? Password { get; set; }
    }
}