using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace BlazorServerMessageWall.Model;

public class MessageModel
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Message { get; set; }
}