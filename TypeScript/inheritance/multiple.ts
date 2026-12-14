// Multiple Inheritance using Interfaces

interface Camera {
    takePhoto(): void;
    recordVideo(): void;
}

interface MusicPlayer {
    playMusic(): void;
    stopMusic(): void;
}

class SmartPhone implements Camera, MusicPlayer {

    brand: string;

    constructor(brand: string) {
        this.brand = brand;
    }

    makeCall(): void {
        console.log(`${this.brand} is making a call.`);
    }

    takePhoto(): void {
        console.log(`${this.brand} is taking a photo.`);
    }

    recordVideo(): void {
        console.log(`${this.brand} is recording a video.`);
    }

    playMusic(): void {
        console.log(`${this.brand} is playing music.`);
    }

    stopMusic(): void {
        console.log(`${this.brand} stopped the music.`);
    }
}

const phone = new SmartPhone("Samsung");

console.log(`Brand: ${phone.brand}`);

phone.makeCall();
phone.takePhoto();
phone.recordVideo();
phone.playMusic();
phone.stopMusic();