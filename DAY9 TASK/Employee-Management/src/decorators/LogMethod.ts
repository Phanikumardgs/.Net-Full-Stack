
export function LogMethod(
    target: Object,
    propertyKey: string,
    descriptor: PropertyDescriptor
): void {

    const originalMethod = descriptor.value;

    descriptor.value = function (...args: any[]) {

        console.log("\nMethod Decorator Executed!");
        console.log("Method Name:", propertyKey);
        console.log("Method is running...");

        return originalMethod.apply(this, args);
    };
}
