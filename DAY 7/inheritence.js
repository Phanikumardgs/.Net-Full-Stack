"use strict";
class Demo {
    title = "Demo Super Class";
    display() {
        console.log("This is Display function present in Demo Class");
    }
}
class Test extends Demo {
    thiru = "sub class";
    testMethod() {
        console.log("This is Test Method Present in Sub Class");
    }
}
class project extends Test {
    projectProperties() {
        console.log("This is the properties");
    }
}
let t1 = new project();
t1.display();
t1.testMethod();
t1.projectProperties();
console.log(t1.title);
console.log(t1.thiru);
