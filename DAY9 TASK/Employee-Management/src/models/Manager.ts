
import Employee from "./Employee";

// Named Export
export class Manager {

    public managerId: number;
    public managerName: string;
    public department: string;

    constructor(
        managerId: number,
        managerName: string,
        department: string
    ) {

        this.managerId = managerId;
        this.managerName = managerName;
        this.department = department;
    }

    public displayManager(): void {

        console.log("Manager ID:", this.managerId);
        console.log("Manager Name:", this.managerName);
        console.log("Department:", this.department);
    }
}

// Named Function Export
export function assignManager(employee: Employee): void {

    console.log(
        `${employee.name} is assigned to a manager.`
    );
}
