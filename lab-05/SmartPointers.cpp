#include <iostream>
#include <memory>
#include <utility>
using namespace std;
class Base
{
    public:
    Base(){
        cout<<"Base()"<<endl;
    }
    Base(Base *obj){
        cout<<"Base(Base *obj)"<<endl;
    }
    int x=10;
    
    virtual ~Base() {
        cout<<"~Base()"<<endl;

    }
};
unique_ptr<Base> func1(unique_ptr<Base> obj){
    obj->x=50;
    return obj;
}
int main()
{
    unique_ptr<Base> ptr1 = make_unique<Base>();// создался Base новый

    ptr1->x = 50;// поставили x
    unique_ptr<Base> ptr2 = move(ptr1); //  передали права на адрес другому указателю
    
    cout << ptr2->x << endl;

    return 0;
}
