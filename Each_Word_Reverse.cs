using System.Text;
using System.Linq;
Each_Word_reverse();
void Each_Word_reverse()
{
    string str="My Name is Thanzila Ulfath";
    string[] strword=str.Split(' ');
    char[] c;
    StringBuilder res=new StringBuilder();
    for(int i=0; i<strword.Length;i++)
    {
        c=strword[i].ToCharArray();
        Array.Reverse(c);
        res.Append(c).Append(' ');
    }
    string revstr= res.ToString().Trim();
    Console.WriteLine(revstr);
    string strLinq=().Select().Where();
    Console.WriteLine(strLinq);
}
