#include <iostream>
#include <memory>
#include <utility>
using namespace std;

class Base
{
public:
    int x = 10;

    Base() {
        cout << "Base()" << endl;
    }

    ~Base() {
        cout << "~Base(), x = " << x << endl;
    }
};

unique_ptr<Base> func1()
{
    unique_ptr<Base> obj = make_unique<Base>();
    obj->x = 50;
    return obj;
}

void func2(unique_ptr<Base>& obj)
{
    obj->x = 60;
}


void func3(unique_ptr<Base> obj)
{
    obj->x = 70;
    cout << "Leaving func3" << endl;
} 

shared_ptr<Base> func4()
{
    shared_ptr<Base> obj = make_shared<Base>();
    obj->x = 80;
    return obj;
}


void func5(shared_ptr<Base> obj)
{
    cout << "func5, owners = " << obj.use_count() << endl;
    obj->x = 90;
}


void func6(const shared_ptr<Base>& obj)
{
    cout << "func6, owners = " << obj.use_count() << endl;
}

int main()
{
    cout << "1. Local object and unique_ptr" << endl;
    unique_ptr<Base> ptr;
    {
        Base local;
        ptr = func1();
        cout << "End of block" << endl;
    } 

    cout << "After func1: x = " << ptr->x << endl;
    func2(ptr);
    cout << "After func2: x = " << ptr->x << endl;

    func3(std::move(ptr));
    if (ptr == nullptr)
        cout << "After func3: ptr is empty" << endl;

    cout << "\n2. shared_ptr" << endl;
    shared_ptr<Base> ptr1 = func4();
    cout << "After func4, owners = " << ptr1.use_count() << endl;

    shared_ptr<Base> ptr2 = ptr1;
    cout << "After copy, owners = " << ptr1.use_count() << endl;

    func5(ptr1);
    cout << "After func5, owners = " << ptr1.use_count() << endl;
    func6(ptr1);

    ptr1.reset();
    cout << "After ptr1.reset(), owners = " << ptr2.use_count() << endl;
    cout << "ptr2->x = " << ptr2->x << endl;

    ptr2.reset(); 
    cout << "End of main" << endl;
    return 0;
}
