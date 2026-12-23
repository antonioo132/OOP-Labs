#include <iostream>
using namespace std;
class Base
{
public:
    Base()
    {
        cout << "Base()" << endl;
    }

    void method()
    {
        cout << "Base::method()" << endl;
    }

    virtual void method1()
    {
        cout << "Base::method1()" << endl;
        method();
    }

    void test()
    {
        cout << "Base::test()" << endl;
        method();  
        method1(); 
    }

    virtual ~Base()
    {
        cout << "~Base()" << endl;
    
        method1(); 
    }
};

class Desc : public Base
{
public:
    Desc()
    {
        cout << "Desc()" << endl;
    }

  
    void method()
    {
        cout << "Desc::method()" << endl;
    }

    void method1() override
    {
        cout << "Desc::method1()" << endl;
        method(); 
    }
    
    ~Desc() override
    {
        cout << "~Desc()" << endl;
    }
};

int main()
{
    cout << "1. new Desc" << endl;
    Desc* ptr2 = new Desc();
    Base* ptr = ptr2;

    cout << "\n2. method()" << endl;
    ptr->method();
    ptr2->method();

    cout << "\n3. method1()" << endl;
    ptr->method1();
    ptr2->method1();

    cout << "\n4. test()" << endl;
    ptr2->test();

    cout << "\n5. Base::method1()" << endl;
    ptr->Base::method1(); 

    cout << "\n6. delete" << endl;
    delete ptr;

    return 0;
}
