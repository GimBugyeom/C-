using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// 지난주 복습, 변수 - 함수
//변수 : 컴퓨터에 어떠한 타임으로 데이터를 저장할지 기억하게 하는 방법. Int, float, string Char + 이름
//함수 : 반복적으로 사용되는 코드 뭉치를 하나의 이름으로 사용할 수 있도록 하는 방법
//Plus(int a, int b);
//처음부터 다시 만들까요?: 이미 있는 내용에서 추가, 코드 뭉치를 만들었다고 가정하기.
//4곳, 5줄짜리 코드를 하나의 코드로 만드는 것. 반복을 이렇게 없앨 것인가?

//클래스는 무엇인가? 아이템
//클래스 문법
//(1) 맴버 변수, 맴버 함수(메소드 method) 이루어져 있다. -변수와 함수를 선언해야 한다.
//(2) 맴버 변수를 선언을 할 때 (접근 지정지) + (변수 타임) + (변수 이름)

//접근 지정자 무엇인가요? 어떻게 접근을 할 수 있는가?
// - 공유 기능 public
// - 외부에 사용하지 마세요 private
// - 위부도 사용을 보호, 자식은 허용,  protected

class info 
{
    public string name;
    public int publishDay;

    public info(string name, int publishDay)
    {
        this.name = name;
        this.publishDay = publishDay;
    }
}

class Phone
{
    public string type;
    public string machineName;
    public int publishYear;

    public Phone(string type, string machineName, int publishYear)
    {
        this.type = type;
        this.machineName = machineName;
        this.publishYear = publishYear;
    }
}

class PhoneManager
{
    Phone iphone = new Phone("아이폰", "15PRO", 2023);
    Phone galaxy = new Phone("갤럭시", "S24", 2024);
}