// Single Inheritance
// Parent class -> Child class

class Person {
    name: string;
    age: number;

    constructor(name: string, age: number) {
        this.name = name;
        this.age = age;
    }

    displayPerson(): void {
        console.log(`Name: ${this.name}`);
        console.log(`Age: ${this.age}`);
    }
}

class Student extends Person {
    rollNo: number;
    course: string;

    constructor(name: string, age: number, rollNo: number, course: string) {
        super(name, age);
        this.rollNo = rollNo;
        this.course = course;
    }

    attendClass(): void {
        console.log(`${this.name} is attending ${this.course} class.`);
    }
}

const student = new Student("Phani", 21, 101, "Computer Science");

student.displayPerson();
console.log(`Roll No: ${student.rollNo}`);
console.log(`Course: ${student.course}`);
student.attendClass();