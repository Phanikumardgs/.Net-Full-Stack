
export function LogClass(target: Function): void {
    console.log("================================");
    console.log("Class Decorator Executed!");
    console.log("Decorated Class Name:", target.name);
    console.log("================================");
}
