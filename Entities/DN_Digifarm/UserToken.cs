using System;
using System.Collections.Generic;

namespace DN_Digifarm_API.Entities.DN_Digifarm;

public partial class UserToken
{
    public int Id { get; set; }

    public string? Email { get; set; }

    public string? Token { get; set; }

    public DateTime? CreatedDate { get; set; }
}
