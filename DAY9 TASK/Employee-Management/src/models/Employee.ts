
import { LogClass } from "../decorators/LogClass";
import { Required } from "../decorators/Required";

// Union Type
export type EmployeeStatus = "Active" | "Inactive";

// Interface
export interface EmployeeProfile {
    age: number;
    address?: string;
}

// Class Decorator
@LogClass
export default class Employee {

    // Property Decorators
    @Required
    public id!: number;

    @Required
    public name!: string;

    @Required
    public email!: string;

    // Primitive Types
    public salary: number;
    public isActive: boolean;

    // Array Type
    public skills: string[];

    // Union Type
    public status: EmployeeStatus;

    // Object Type
    public profile: EmployeeProfile;

    constructor(
        id: number,
        name: string,
        email: string,
        salary: number,
        skills: string[],
        profile: EmployeeProfile
    ) {

        this.id = id;
        this.name = name;
        this.email = email;
        this.salary = salary;
        this.skills = skills;
        this.profile = profile;

        this.isActive = true;
        this.status = "Active";
    }

    // Function with return type
    public displayDetails(): string {

        return `
        Employee ID: ${this.id}
        Employee Name: ${this.name}
        Email: ${this.email}
        Salary: ${this.salary}
        Skills: ${this.skills.join(", ")}
        Active: ${this.isActive}
        Status: ${this.status}
        Age: ${this.profile.age}
        Address: ${this.profile.address ?? "Not provided"}
        `;
    }
}
