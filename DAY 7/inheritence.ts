class Demo {
    title: string = "Demo Super Class";

    display(): void {
        console.log("This is Display function present in Demo Class");
    }
}

class Test extends Demo {
    thiru: string="sub class";
    testMethod(): void {
        console.log("This is Test Method Present in Sub Class");
    }
}
class project extends Test{


    projectProperties(): void{
        console.log("This is the properties");
        
    }
}
let t1 = new project();

t1.display();
t1.testMethod();
t1.projectProperties();
console.log(t1.title);
console.log(t1.thiru
);

