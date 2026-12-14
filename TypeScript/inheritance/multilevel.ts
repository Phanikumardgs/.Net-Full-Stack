// Multilevel Inheritance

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

    constructor(
        name: string,
        age: number,
        rollNo: number,
        course: string
    ) {
        super(name, age);
        this.rollNo = rollNo;
        this.course = course;
    }

    attendClass(): void {
        console.log(`${this.name} is attending class.`);
    }
}

class GraduateStudent extends Student {
    researchTopic: string;

    constructor(
        name: string,
        age: number,
        rollNo: number,
        course: string,
        researchTopic: string
    ) {
        super(name, age, rollNo, course);
        this.researchTopic = researchTopic;
    }

    submitThesis(): void {
        console.log(`${this.name} submitted thesis on ${this.researchTopic}.`);
    }

    publishPaper(): void {
        console.log(`${this.name} published a research paper.`);
    }
}

const graduateStudent = new GraduateStudent(
    "Phani",
    21,
    101,
    "Computer Science",
    "Generative AI"
);

graduateStudent.displayPerson();
console.log(`Roll No: ${graduateStudent.rollNo}`);
console.log(`Course: ${graduateStudent.course}`);
console.log(`Research Topic: ${graduateStudent.researchTopic}`);

graduateStudent.attendClass();
graduateStudent.submitThesis();
graduateStudent.publishPaper();
export {};