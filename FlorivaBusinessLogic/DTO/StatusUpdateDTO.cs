using System.ComponentModel.DataAnnotations;

namespace FlorivaBusinessLogic.DTO
{
   
    public class StatusUpdateDTO
    {
        [Required, StringLength(20)]
        public string Status { get; set; }
    }
}