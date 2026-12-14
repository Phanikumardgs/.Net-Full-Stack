"use strict";
// Single Inheritance
// Parent class -> Child class
class Person {
    name;
    age;
    constructor(name, age) {
        this.name = name;
        this.age = age;
    }
    displayPerson() {
        console.log(`Name: ${this.name}`);
        console.log(`Age: ${this.age}`);
    }
}
class Student extends Person {
    rollNo;
    course;
    constructor(name, age, rollNo, course) {
        super(name, age);
        this.rollNo = rollNo;
        this.course = course;
    }
    attendClass() {
        console.log(`${this.name} is attending ${this.course} class.`);
    }
}
const student = new Student("Phani", 21, 101, "Computer Science");
student.displayPerson();
console.log(`Roll No: ${student.rollNo}`);
console.log(`Course: ${student.course}`);
student.attendClass();
