reverseString();
void reverseString()
{
    string str = "Hello, World!";
    char[] charArray = str.ToCharArray();
    Array.Reverse(charArray);
    string resstr=new string(charArray);
    Console.WriteLine(resstr);
    
}