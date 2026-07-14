using System;
using System.Collections.Generic;

namespace Ahl_AlHayya.Data;

public partial class Setting
{
    public int SettingId { get; set; }

    public string SettingKey { get; set; } = null!;

    public string? SettingValue { get; set; }
}
