using System;
using TMPro;
using System.Collections.Generic;

public static class EnumDropdownHelper
{
    public static void PopulateDropdownFromEnum<T>(TMP_Dropdown dropdown) where T : Enum
    {
        dropdown.ClearOptions();
        string[] enumNames = Enum.GetNames(typeof(T));
        List<TMP_Dropdown.OptionData> options = new ();

        foreach (string enumName in enumNames)
        {
            options.Add(new (enumName));
        }

        dropdown.AddOptions(options);
    }
}