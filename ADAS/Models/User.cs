using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ADAS.Models;

public partial class User
{
    public int Id { get; set; }

    public string? UserId { get; set; }
    //[DataType(DataType.Password)]
    public string? Password { get; set; }

   
}
