################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/port.c 

SRC_SRCS += \
../src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/port_asm.src 

SRC_DEPS += \
src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/port_asm.d 

ASSEMBLER_OBJS += \
src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/port_asm.obj 

COMPILER_OBJS += \
src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/port.obj 

C_DEPS += \
src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/port.d 

# Each subdirectory must supply rules for building sources it contributes
src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/%.obj: ../src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/%.c src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/Compiler.sub
	@echo 'Scanning and building file: $<'
	ccrx -subcommand="src\FreeRTOS\Source\portable\Renesas\RX700v3_DPFPU\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	ccrx -subcommand="src\FreeRTOS\Source\portable\Renesas\RX700v3_DPFPU\cSubCommand.tmp" "$<"


src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/%.obj: ../src/FreeRTOS/Source/portable/Renesas/RX700v3_DPFPU/%.src 
	@echo 'Scanning and building file: $<'
	asrx -subcommand="src\FreeRTOS\Source\portable\Renesas\RX700v3_DPFPU\srcDepSubCommand.tmp" -MF="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	asrx -subcommand="src\FreeRTOS\Source\portable\Renesas\RX700v3_DPFPU\srcSubCommand.tmp" -output="$(@:%.d=%.obj)" "$<"


