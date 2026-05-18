using System;

public static class LogAnalysis 
{
    // TODO: define the 'SubstringAfter()' extension method on the `string` type
    public static  string SubstringAfter(this string log, string subStr)
    {
       int index = log.IndexOf(subStr) + subStr.Length;
       return log.Substring(index);
    }
    // TODO: define the 'SubstringBetween()' extension method on the `string` type
    public static string SubstringBetween(this string log, string ini, string end)
    {
        int indexIni = log.IndexOf(ini) ;
        int indexEnd = log.IndexOf(end);
     
        return log.Substring(indexIni + ini.Length , (indexEnd - indexIni) - ini.Length);
        
    }
    // TODO: define the 'Message()' extension method on the `string` type
    public static string Message(this string log)
    {
        
        return log.SubstringAfter(": ");
    }

    // TODO: define the 'LogLevel()' extension method on the `string` type
    public static string LogLevel(this string log)
    {
        return log.SubstringBetween("[","]");
    }
}