// Hybrid Inheritance
// Demonstrated using class inheritance + interface implementation

class Person {
    name: string;
    age: number;

    constructor(name: string, age: number) {
        this.name = name;
        this.age = age;
    }

    displayDetails(): void {
        console.log(`Name: ${this.name}`);
        console.log(`Age: ${this.age}`);
    }
}

class Student extends Person {
    rollNo: number;

    constructor(
        name: string,
        age: number,
        rollNo: number
    ) {
        super(name, age);
        this.rollNo = rollNo;
    }

    attendClass(): void {
        console.log(`${this.name} is attending class.`);
    }
}

class Teacher extends Person {
    subject: string;

    constructor(
        name: string,
        age: number,
        subject: string
    ) {
        super(name, age);
        this.subject = subject;
    }

    teach(): void {
        console.log(`${this.name} is teaching ${this.subject}.`);
    }
}

interface Researcher {
    conductResearch(): void;
}

class ResearchStudent extends Student implements Researcher {

    researchTopic: string;
    subject: string;

    constructor(
        name: string,
        age: number,
        rollNo: number,
        subject: string,
        researchTopic: string
    ) {
        super(name, age, rollNo);
        this.subject = subject;
        this.researchTopic = researchTopic;
    }

    teach(): void {
        console.log(`${this.name} is teaching ${this.subject}.`);
    }

    conductResearch(): void {
        console.log(`${this.name} is conducting research.`);
    }

    submitThesis(): void {
        console.log(
            `${this.name} submitted thesis on ${this.researchTopic}.`
        );
    }
}

const researcher = new ResearchStudent(
    "Phani",
    21,
    101,
    "Artificial Intelligence",
    "Generative AI"
);

researcher.displayDetails();

console.log(`Roll No: ${researcher.rollNo}`);
console.log(`Subject: ${researcher.subject}`);
console.log(`Research Topic: ${researcher.researchTopic}`);

researcher.attendClass();
researcher.teach();
researcher.conductResearch();
researcher.submitThesis();
export {};