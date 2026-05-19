/*
[Lamda Expression 익명 메서드] / 람다식, 화살표 메서드
- 메서드를 짧게 작성할 수 있다.
- 델리게이트 기반 동작
- Func, Action, Predicate, Event, LINQ 등과 함께 자주 사용

- 한줄일 시 중괄호{}와 return을 생략할 수 있다.
- 어러 줄이면 {}와 return이 필요하다.
- 유니티에서도 자주 볼 수 있다

기본 형태 :  (매개변수) => 실행로드
예시 :       (a, b) => a+b
의미 : a와 b를 받아서 a+b 결과를 리턴한다 : 왼쪽을 이용해서 오른쪽 결과를 만든다(위치에 따라 다름)
*/

/*
=> 화살표 연산자, 람다 연산자 사용처
1. 람다식
2. 프로퍼티
3. 메서드
4. 생성자
5. switch 표현식

//프로퍼티에서 get을 만든다?
public int HP
{
    get 
    {
        return hp;
    }
}

위와 같은 읽기 전용 프로퍼티를 간략하게 한 줄로 표현 가능!
public int HP => hp;
*/

/*
[람다식 주의사항]
1. 너무 긴 코드는 람다식으로 만들지 않는 것이 좋다.
2. 여러 번 재사용해야 하는 기능은 일반 메서드가 더 좋다.

3. 짧은 조건식, 짧은 계산식, 이벤트 처리에는 람다식이 편하다.
4. LINQ와 함께 사용 시 데이터 검색, 필터, 정렬 코드가 짧아진다.

-
*/
namespace day22
{
    internal class Program
    {
        static int Add(int a, int b)
        {
            return a + b;
        }
        static bool isEven(int number)
        {
            return number % 2 == 0;
        }

        static void Main()
        {
            int result = Add(1, 2);

            //람다로 표현
            //add는 람다식 이름이 아님(Func 델리게이트의 변수 이름)
            //(a, b) => a + b; 여기가 람다식
            Func<int, int, int> add = (a, b) => a + b;
            int result2 = add(1, 2);
            Console.WriteLine("람다식으로 : " + result2);

            //매개변수가 1개인 경우
            //매개변수가 1개면 괄호 생략 가능
            // (x) => x * 2;
            // x => x * 2;     동일
            Func<int, int> doubleValue = x => x * 2;

            //실행코드가 여러줄인 경우, 리턴 값이 있다면
            //중괄호로 열고 닫아야 한다, 리턴도 직접 써야한다.
            Func<int, int, int> add1 = (a, b) =>
            {
                Console.WriteLine("숫자를 더한다");
                int result = a + b;
                return result;
            };

            //중괄호 람다식
            Action<string> print = message =>
            {
                Console.WriteLine(message);
            };
            print("안녕하세용");
            //한줄일 경우 중괄호 생략 가능
            Action<string> print2 = message => Console.WriteLine(message);

            //매개변수가 없는 람다식
            //매개변수가 없으면 ()를 반드시 작성
            Action attack = () => Console.WriteLine("공격");

            //Predicate<T>
            //T 값을 받고 bool값 리턴하는 델리게이트(조건검사)
            //주로 조건 검사에 활용한다
            Predicate<int> isEven = number => number % 2 == 0;
            Console.WriteLine("10은 짝수입니까? :" + isEven(10));
            Console.WriteLine("7은 짝수입니까? :" + isEven(7));
        }
    }
}