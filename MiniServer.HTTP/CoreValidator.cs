using System;
public class CoreValidator {
    public static void ThrowIfNull(object obj, string name) { if (obj == null) throw new ArgumentNullException(name); }
}