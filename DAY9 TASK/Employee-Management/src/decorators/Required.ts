
export function Required(
    target: Object,
    propertyKey: string | symbol
): void {

    const storageKey = Symbol(String(propertyKey));

    console.log("Required Decorator Applied:", String(propertyKey));

    Object.defineProperty(target, propertyKey, {

        get: function () {
            return (this as any)[storageKey];
        },

        set: function (value: any) {

            if (
                value === undefined ||
                value === null ||
                (typeof value === "string" && value.trim() === "")
            ) {
                throw new Error(
                    `${String(propertyKey)} is required!`
                );
            }

            (this as any)[storageKey] = value;
        },

        enumerable: true,
        configurable: true
    });
}
