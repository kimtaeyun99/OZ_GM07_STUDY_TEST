/*
[LINQ]
- 컬렉션 데이터를 쉽게 검색, 정렬, 변환, 집계하는 기능
- 코드가 간결해짐, 데이터 처리에 편리
- 디버깅 어려움
- 체이닝 가능 : where, OrderBy, Select 등 여러 기능을 이어서 사용할 수 있다.
- (너무 길면 오히려 해석이 까다로움)
- 편의성 중심 기능(읽기 쉬운 코드를 만들땐 좋으나, 성능 면에선 for문이 낫다)

- 반복문, if문을 직접 만들지 않아도 된다
- 목적을 찾을 수 있다
- 데이터 검색, 등을 간단하게 찾을 수 있다

[사용처]
- 데이터 검색, 조건 필터링, 정렬, UI에 보여줄 목록, 랭킹 정렬, 퀘스트 목록 필터링 등
- 인벤토리 검색, 스크립터블 오브젝트(SO 데이터 검사 등)

[주의사항]
- 유니티에서 Update는 매 프레임 호출되기 때문에 Update 안에서는 피할 것, FixedUpdate도
- 실시간 물리연산에서도 피할 것.
- 실시간 전투x, 모바일 최적화가 중요할 시x, 가독성이 떨어질 수 있다.
- 코드가 짧아 보여도, 실제론 데이터를 하나씩 검사한다.
- GC 발생 가능성 있다
- 체이닝이 길어지면 디버깅이 어려워질 수 있다. (중간결과 확인 어려움)
- 탄막, 투사체, 적 탐색 등 반복처리에서 기피

. 유니티에선 for문이 명확할 수 있음(반복구조)
. 정렬 기능 비용이 단순 서칭보다 생각보다 크다...!
. 매 프레임에서 정렬하는거 피하자
. ToList 남발 피하기

void Update()
{
....ToList(); //매 프레임마다 리스트 생성함. 안좋음
}
*/

using System.Globalization;

namespace day22
{
    class Item
    {
        public string Name { get; private set; }
        public string Type { get; private set; }
        public int Price { get; private set; }
        public int AttackPower { get; private set; }
        public Item(string name, string type, int price, int attackPower)
        {
            Name = name;
            Type = type;
            Price = price;
            AttackPower = attackPower;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"{Name} / 타입{Type}: /가격: {Price} / 공격력: {AttackPower}");
        }
    }
    internal class Program01
    {
        static void Main()
        {
            List<Item> inven = new List<Item>();
            inven.Add(new Item("체력 포션", "Potion", 300, 0));
            inven.Add(new Item("마나 포션", "Potion", 500, 0));
            inven.Add(new Item("나무 검", "Weapon", 700, 5));
            inven.Add(new Item("철 검", "Weapon", 1200, 15));
            inven.Add(new Item("전설의 검", "Weapon", 5000, 50));

            //Where() 조건에 맞는 데이터를 필터링
            //ToList() 필터링 결과를 List item으로 변환

            //인벤 안에 아이템들을 하나씩 검사
            //Item.Type == "Weapon"인 아이템만 골라냄
            //ToList()를 통해 필터링 결과를 다시 List<Item>형태로 변환

            //여러 기능을 이어서 쓰는게 체이닝
            List<Item> weapons = inven.Where(item => item.Type == "Weapon").ToList();

            foreach(Item item in weapons)
            {
                item.PrintInfo();
            }

            Console.WriteLine("=========================");

            //LINQ: 여러 기능을 이어서 사용
            var resultItem = inven.Where(Item => Item.Type == "Weapon") //타입이 '웨폰인 아이템만' 남기고
                                  .OrderBy(item => item.Price) //남은 무기 아이템 'Price 기준 정렬'
                                  .Select(item => item.Name); //정렬된 아이템에서 'Name만' 뽑아내겠다
                                  
            //inven 안 아이템들을 공격력 기준 정렬
            //OrderByDescending: 큰 값에서 작은 값 순서대로 정렬
            //공격력이 높은 아이템 먼저
            List<Item> sortedAttack = inven.OrderByDescending(item => item.AttackPower).ToList();
            foreach(Item item in sortedAttack)
            {
                item.PrintInfo();
            }

            Console.WriteLine("=========================");

            //인벤 내 Price가 1000원 이상 아이템만 정렬
            List<Item> expensiveItem = inven.Where(item => item.Price >= 1000).ToList();
            foreach (Item item in expensiveItem)
            {
                item.PrintInfo();
            }

            Console.WriteLine("=========================");

            int[] number1 = { 1, 2, 3, 4, 5, 6 };
            foreach(int number in number1)
            {
                if (number % 2 == 0)
                {
                    Console.WriteLine(number);
                }
            }

            Console.WriteLine("=========================");
            
            int[] number2 = { 1, 2, 3, 4, 5, 6 };
            var evenNumbers = number2.Where(number => number % 2 == 0);

            foreach (int number in evenNumbers)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("=========================");

            //Select: 원본 데이터 가공
            int[] number3 = { 1, 2, 3, 4, 5, 6 };
            var result = number3.Select(number =>
            {
                return number * 10;
            });
            foreach(int number in result)
            {
                Console.WriteLine(number);
            }

            Console.WriteLine("=========================");

            int[] number4 = { 10, 20, 30, 40 };
            //FirstOrDefault: 조건에 맞는 첫번째 데이터를 찾는다.
            //조건에 맞는 값이 있으면 첫번째 값 반환, 없으면 기본값 반환.
            int firstValue = number4.FirstOrDefault(number =>
            {
                return number >= 25;
            });
            Console.WriteLine(firstValue);

            //Any : 조건을 만족하는 데이터가 하나라도 있는지 검사 // bool값 반환, 조건 만족 데이터를 찾는 순간 검사를 멈춘다
            //Count : 조건을 만족하는 데이터의 개수를 센다.
            //ThenBy : orderBy는 1차 정렬하고 ThenBy는 2차 정렬이다.
            //ToList : (실제 리스트 필요 시에만 사용)새 리스트 생성 시 메모리 할당이 일어날 수 있다.
        }
    }
}
