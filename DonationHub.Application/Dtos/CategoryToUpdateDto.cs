using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DonationHub.Application.Dtos
{
    public class CategoryToUpdateDto
    {
        [Required(ErrorMessage = "Arabic name is required.")]
        public string NameAr { get; set; } = string.Empty;
        [Required(ErrorMessage = "English name is required.")]
        public string NameEn { get; set; } = string.Empty;
        public string? DescriptionAr { get; set; }
        public string? DescriptionEn { get; set; }
    }
}
