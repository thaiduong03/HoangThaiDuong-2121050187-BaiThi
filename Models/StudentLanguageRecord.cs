using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HoangThaiDuong_2121050187_BaiThi.Models;

public sealed class StudentLanguageRecord
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập mã sinh viên.")]
    [StringLength(10, MinimumLength = 10, ErrorMessage = "Mã sinh viên phải gồm đúng 10 chữ số.")]
    [RegularExpression("^[0-9]{10}$", ErrorMessage = "Mã sinh viên chỉ được chứa 10 chữ số.")]
    [Display(Name = "Mã sinh viên")]
    public string StudentCode { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập họ tên.")]
    [StringLength(120, ErrorMessage = "Họ tên không vượt quá 120 ký tự.")]
    [Display(Name = "Họ và tên")]
    public string FullName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập lớp.")]
    [StringLength(30, ErrorMessage = "Lớp không vượt quá 30 ký tự.")]
    [Display(Name = "Lớp")]
    public string ClassName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập khóa học.")]
    [StringLength(30, ErrorMessage = "Khóa học không vượt quá 30 ký tự.")]
    [Display(Name = "Khóa học")]
    public string CourseName { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng nhập ngành.")]
    [StringLength(120, ErrorMessage = "Ngành không vượt quá 120 ký tự.")]
    [Display(Name = "Ngành")]
    public string Major { get; set; } = "";

    [Required(ErrorMessage = "Vui lòng chọn ngoại ngữ.")]
    [StringLength(40)]
    [Display(Name = "Ngoại ngữ")]
    public string ForeignLanguage { get; set; } = "Tiếng Anh";

    [Required(ErrorMessage = "Vui lòng nhập loại chứng chỉ/kỳ thi.")]
    [StringLength(50, ErrorMessage = "Loại chứng chỉ không vượt quá 50 ký tự.")]
    [Display(Name = "Chứng chỉ / kỳ thi")]
    public string CertificateType { get; set; } = "";

    [Range(typeof(decimal), "0", "1000", ErrorMessage = "Điểm phải từ 0 đến 1000.")]
    [Column(TypeName = "decimal(7,2)")]
    [Display(Name = "Điểm đạt được")]
    public decimal Score { get; set; }

    [Range(typeof(decimal), "0", "1000", ErrorMessage = "Điểm chuẩn phải từ 0 đến 1000.")]
    [Column(TypeName = "decimal(7,2)")]
    [Display(Name = "Điểm chuẩn đầu ra")]
    public decimal RequiredScore { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Ngày thi")]
    public DateTime? ExamDate { get; set; }

    [NotMapped]
    [Display(Name = "Kết quả")]
    public bool HasMetStandard => Score >= RequiredScore;
}
