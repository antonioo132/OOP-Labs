#include <iostream>
#include <string>
#include <typeinfo>
using namespace std;

class Base
{
public:
    virtual string classname() {
        return "Base";
    }

    virtual bool isA(string name) {
        return name == "Base";  
    }

    virtual ~Base() = default;
};

class Desc : public Base
{
public:
    string classname() override {
        return "Desc";
    }
// x.classname()=="Desc"
// x.isA("Desc")== true
    bool isA(string name) override {
        return name == "Desc" || Base::isA(name);
    }

    void special() {
        cout << "Desc::special()" << endl;
    }
};

class MoreDesc : public Desc
{
public:
    string classname() override {
        return "MoreDesc";
    }

    bool isA(string name) override {
        return name == "MoreDesc" || Desc::isA(name);
    }
};

void check(Base* ptr)
{
    if (ptr == nullptr) return;

    cout << "\nObject: " << ptr->classname() << endl;
    cout << "classname() == Desc: " << (ptr->classname() == "Desc") << endl;
    cout << "isA(Desc): " << ptr->isA("Desc") << endl;
    cout << "isA(Base): " << ptr->isA("Base") << endl;

    
    cout << "Manual check: ";
    if (ptr->isA("Desc")) {
        Desc* d = static_cast<Desc*>(ptr);
        d->special();
    } else {
        cout << "skipped" << endl;
    }

    Desc* d = dynamic_cast<Desc*>(ptr);
    cout << "dynamic_cast<Desc*>: ";
    if (d != nullptr) {
        d->special();
    } else {
        cout << "nullptr" << endl;
    }

    cout << "dynamic_cast<Desc&>: ";
    try {
        Desc& ref = dynamic_cast<Desc&>(*ptr);
        ref.special();
    } catch (const bad_cast&) {
        cout << "bad_cast" << endl;
    }
}

int main()
{
    cout << boolalpha;
    Base b;
    Desc d;
    MoreDesc m;
    cout<<b.isA("Desc")<<endl;
    // check(&b);
    // check(&d);
    // check(&m);
    return 0;
}
