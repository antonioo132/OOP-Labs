#include <iostream>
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
Base func1(){
        Base obj;
        obj.x=50;
        return obj;
    }
Base* func2(){
    Base* obj=new Base();
    obj->x=60;
    return obj;
}
Base func3(){
    Base* b=new Base;
    b->x=70;
    Base copy= *b;
    delete b;
    return copy;
}


int main(){
    Base b=func3();
    
    cout<<b.x<<endl;
    return 0;
}