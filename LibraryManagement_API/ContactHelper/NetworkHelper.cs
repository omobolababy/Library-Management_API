namespace LibraryManagement_API.ContactHelper;

public class NetworkHelper
{
    public static string GetNetwork(string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(phoneNumber))
            return null;

        phoneNumber = phoneNumber.Trim();

        if (phoneNumber.StartsWith("0803") ||
            phoneNumber.StartsWith("0703") ||
            phoneNumber.StartsWith("0903") ||
            phoneNumber.StartsWith("0806") ||
            phoneNumber.StartsWith("0706") ||
            phoneNumber.StartsWith("0813") ||
            phoneNumber.StartsWith("0816") ||
            phoneNumber.StartsWith("0810") ||
            phoneNumber.StartsWith("0814") ||
            phoneNumber.StartsWith("0906"))
        {
            return "MTN";
        }

        if (phoneNumber.StartsWith("0805") ||
            phoneNumber.StartsWith("0705") ||
            phoneNumber.StartsWith("0815") ||
            phoneNumber.StartsWith("0811") ||
            phoneNumber.StartsWith("0905"))
        {
            return "GLO";
        }

        if (phoneNumber.StartsWith("0802") ||
            phoneNumber.StartsWith("0701") ||
            phoneNumber.StartsWith("0708") ||
            phoneNumber.StartsWith("0812") ||
            phoneNumber.StartsWith("0902") ||
            phoneNumber.StartsWith("0901") ||
            phoneNumber.StartsWith("0904") ||
            phoneNumber.StartsWith("0907"))
        {
            return "AIRTEL";
        }

        if (phoneNumber.StartsWith("0809") ||
            phoneNumber.StartsWith("0817") ||
            phoneNumber.StartsWith("0818") ||
            phoneNumber.StartsWith("0908") ||
            phoneNumber.StartsWith("0909"))
        {
            return "9MOBILE";
        }

        return null;
    }

    public static bool IsValidPhoneNumber(string phoneNumber)
    {
        return !string.IsNullOrWhiteSpace(phoneNumber)
               && phoneNumber.Length == 11
               && phoneNumber.All(char.IsDigit);
    }
}