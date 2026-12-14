export abstract class User {
    public userId: number;
    public name: string;
    public email: string;
    protected userType: string;

    constructor(userId: number, name: string, email: string, userType: string) {
        this.userId = userId;
        this.name = name;
        this.email = email;
        this.userType = userType;
    }

    abstract displayRole(): void;

    public login(): void {
        console.log(`${this.name} logged in successfully.`);
    }

    protected showUserType(): void {
        console.log(`User Type: ${this.userType}`);
    }
}
