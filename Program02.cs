/*
[확장 메서드]
- 기존 클래스에 새로운 메서드를 추가한 것처럼 사용할 수 있는 문법
- 실제로 기존 클래스를 수정하는 건 X (확장)
- 외부 static 클래스에 static 메서드를 만들어서 확장 메서드처럼 사용

[언제 사용하나?]
자주 쓰는 문자열 처리(확장해서 사용하면 편함)
List 관련, 숫자 검사, 게임 데이터 편의 기능
유니티(Transform, Vector3 등)

string txt = "Hello";
text.ReverseString();
위 코드는 string 클래스 안에 ReverseString()이 있는 것 처럼 보이지만 실제로는 없음!
실제로는 별도로 정의한 클래스에 있는 static메서드를 호출하는 것.

1. 확장 메서드는 반드시 static 클래스 안에 작성해야 한다.
2. 확장 메서드도 반드시 static 메서드여야 한다.
3. 첫번째 매개변수 앞에 this 키워드를 붙인다.
4. (this를 썼다면)this 뒤에 확장하고 싶은 타입을 작성.

+ 너무 많이 사용하면 코드 추적이 어려워진다.

기본 형태
public static class ExtensionClass
{
    public static 반환형 메서드이름(this 확장타입 변수명, 추가매개변수)
    {
        //메서드 구현
    }
}
public static int WordCount(this string str)
{
    return str.Split(' ').Length;
}
*/
namespace day22
{
    public static class StringExtensions
    {
        public static string ReverseString(this string str)
        {
            //문자열이 null이거나 비어있으면
            if(string.IsNullOrEmpty(str))
            {
                return str;
            }
            //문자열을 문자배열로 변환
            char[] array = str.ToCharArray();
            //문자 배열 뒤집기
            Array.Reverse(array);
            //뒤집힌 문자 배열을 다시 문자열로 만들기
            return new string(array);
        }
        public static int WordCount(this string str)
        {
            if(string.IsNullOrWhiteSpace(str))
            {
                return 0;
            }
            //공백을 기준으로 문자열을 나눔
            //RemoveEmptyEntries : 연속된 공백때문에 생기는 빈 문자열 제거
            string[] words = str.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            return words.Length;
        }

        //문자열 길이가 특정 길이보다 긴지 확인
        public static bool isLonger(this string str, int length)
        {
            if (str == null) return false;
            return str.Length > length;
        }
    }

    //모든 리스트에서 PrintAll을 호출할 수 있게 만든 확장메서드
    public static class ListExtensions
    {
        public static void PrintAll<T>(this List<T> list)
        {
            if (list == null) return;
            if (list.Count == 0)
            {
                Console.WriteLine("리스트가 비어있다.");
                return;
            }
            foreach(T item in list)
            {
                Console.WriteLine(item);
            }
        }
    }
    
    public static class IntExtensions
    {
        public static bool IsEven(this int number)
        {
            return number % 2 == 0;
        }
        public static bool IsOdd(this int number)
        {
            return number % 2 != 0;
        }
    }
    internal class Program02
    {
        static void Main()
        {
            string original = "Hello, World";
            //string 클래스에 ReverseString은 없지만 확장 메서드 덕에 있는 것처럼 사용
            string reverseStr = original.ReverseString();
            Console.WriteLine(reverseStr);

            string text = "Hello World extension method";
            Console.WriteLine(text.WordCount());

            int number = 10;
            Console.WriteLine(number.IsEven());

            List<string> name = new List<string>()
            {
                "홍길동",
                "홍길서",
                "홍길남",
                "홍길북"
            };
            name.PrintAll();

            //사용자 편의를 위해 정의해서 사용
        }
    }
}
