#include <iostream>
using namespace std;

class Base
{
public:
    int x = 10;

    Base() {
        cout << "Base()" << endl;
    }

    Base(Base* obj) {
        x = obj->x;
        cout << "Base(Base*)" << endl;
    }

    Base(Base& obj) {
        x = obj.x;
        cout << "Base(Base&)" << endl;
    }

    virtual ~Base() {
        cout << "~Base(), x = " << x << endl;
    }
};

class Desc : public Base
{
public:
    int y = 20;

    Desc() {
        cout << "Desc()" << endl;
    }

    Desc(Desc* obj) : Base(obj) {
        y = obj->y;
        cout << "Desc(Desc*)" << endl;
    }

    Desc(Desc& obj) : Base(obj) {
        y = obj.y;
        cout << "Desc(Desc&)" << endl;
    }

    ~Desc() override {
        cout << "~Desc(), y = " << y << endl;
    }
};


void check(Base& obj)
{
    cout << "x = " << obj.x;
    Desc* ptr = dynamic_cast<Desc*>(&obj);
    if (ptr != nullptr)
        cout << ", type = Desc, y = " << ptr->y << endl;
    else
        cout << ", type = Base" << endl;
}

void func1(Base obj)
{
    cout << "func1: ";
    obj.x = 50;
    check(obj);
}

void func2(Base* obj)
{
    cout << "func2: ";
    if (obj == nullptr) {
        cout << "nullptr" << endl;
        return;
    }
    obj->x = 70;
    check(*obj);
}


void func3(Base& obj)
{
    cout << "func3: ";
    obj.x = 100;
    check(obj);
}

int main()
{
    Base b;
    Desc d;

    cout << "\n1. Base" << endl;
    func1(b);
    cout << "After func1: b.x = " << b.x << endl;
    func2(&b);
    cout << "After func2: b.x = " << b.x << endl;
    func3(b);
    cout << "After func3: b.x = " << b.x << endl;

    cout << "\n2. Desc" << endl;
    func1(d);
    cout << "After func1: d.x = " << d.x << endl;
    func2(&d);
    cout << "After func2: d.x = " << d.x << endl;
    func3(d);
    cout << "After func3: d.x = " << d.x << endl;

    cout << "\n3. Constructors" << endl;
    {
        Base b2(&b);
        Desc d2(&d);
        Desc d3(d);
        cout << "End of block" << endl;
    }

    cout << "\n4. End of main" << endl;
    return 0;
}
