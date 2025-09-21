## E-mobility Seat Controller project


## The **E-mobility Seat Controller** project is designed to make car seats easier and more comfortable to adjust by controlling **height, distance, and incline**.  

At its core, the system uses an **STM microcontroller** as the master, running **FreeRTOS** and an **RTE (Runtime Environment)** to manage real-time events.  
It supports different tasks such as:
- **Manual Mode**: Adjust seat directly via control switches.  
- **Automatic Mode**: Recall and apply pre-saved seat positions.  
- **Mode Manager / Switch**: Handles transitions between manual and automatic modes. 
- **I2C and SPI Send**: Used to transmit signals to the Bridge and the EEProm at the specified time and they occur with low priority.  

Additional MCUs:  
- **Arduino Bridge ("Bus Sniffer")**: Communicates between STM and the external application via **I2C**.  
- **Arduino EEPROM Module**: Connects to the STM via **SPI** to handle data persistence, supporting:  
  - Read/Write Byte  
  - Read all hexa/decimal Bits  
  - Write All starting from 0 
  - Write All using range of adresses 
  - Erase to zero/ range

This design enables **real-time responsiveness**, **persistent storage**, and **flexible operation** modes compared to basic seat controllers.

## Badges  (CI/CD)
On some READMEs, you may see small images that convey metadata, such as whether or not all the tests are passing for the project. You can use Shields to add some to your README. Many services also have instructions for adding a badge.

## Visuals
![alt text](image.png)

## Installation
1. Clone the repository:
   ```bash
   git clone https://gitlab.com/meetup_group-e-mobility/seat_controller_ecu.git
   cd seat-controller
2. Flash STM firmware using STM32CubeProgrammer.
3. Upload Arduino sketches (Bridge & EEPROM) using Arduino IDE.
4. Connect hardware according to the wiring diagram included in the visuals. 
5. Launch the application to communicate with the system.

## Requirements
1. STM32 microcontroller (FreeRTOS + RTE)
2. Arduino UNO (Bridge – I2C)
3. Arduino UNO (EEPROM – SPI)
4. Companion PC/mobile application
5. Visual studio code with C# extension and Ardiono IDE for Application and Arduino

## Usage
The STM communicates with the Bridge Arduino, which forwards messages to the application.
STM → Bridge Commands
1. Alive Message:
Sent periodically with:
Timestamp/ Counter

2. Target Commands:
Sent once per change:
Seat height target/ Incline target/ Slide target

3. Periodic Updates:
Current values of: 
Height/ Incline/ Slide

4. Control Request:
Command to adjust the three seat parameters to new requested values.

5. Fault Messages (Fault 1, Fault 2):
Sent once upon fault detection. Includes diagnostic data, which is also stored in EEPROM for later retrieval including the error source (eg, out of range, time ran out)

The EEPROM is used to include each value in its specified byte or range of bits such as: 
WA 0x20 - 3 - 10 **Writes 10 starting form 0x20 for 3 bytes**

## Support
Tell people where they can go to for help. It can be any combination of an issue tracker, a chat room, an email address, etc.

## Roadmap
- Add **safety features** (e.g. failsafe handling).  
- Implement **diagnostic log manager** for error/fault tracking.  
- Integrate **CAN bus support** for compatibility with modern automotive networks.  
- Create **comprehensive unit tests** and hardware-in-the-loop testing setup.  

## Contributing
State if you are open to contributions and what your requirements are for accepting them.

For people who want to make changes to your project, it's helpful to have some documentation on how to get started. Perhaps there is a script that they should run or some environment variables that they need to set. Make these steps explicit. These instructions could also be useful to your future self.

You can also document commands to lint the code or run tests. These steps help to ensure high code quality and reduce the likelihood that the changes inadvertently break something. Having instructions for running tests is especially helpful if it requires external setup, such as starting a Selenium server for testing in a browser.

## Authors and acknowledgment
- **[Moatasem Osama]** – Project Manager & Lead Developer  
- **[Ahmad Yasser]** - Responsible for communication protocols, RTE and FreeArtos
- **[Amr Yasser]** - Developed GUI for the Applications 
- **[Noreen Adham]** - Developing backend/frontend for the EEPROM aaplication using C#
- **[Karen Hany]** - Developing backend/frontend for the bus sniffer aaplication using C#
- **[Haneen Nabil]** - Developed Arduino IDE code and Hardware for the Stm > Bridge Application

## License
For open source projects, say how it is licensed.

## Project status
If you have run out of energy or time for your project, put a note at the top of the README saying that development has slowed down or stopped completely. Someone may choose to fork your project or volunteer to step in as a maintainer or owner, allowing your project to keep going. You can also make an explicit request for maintainers.
