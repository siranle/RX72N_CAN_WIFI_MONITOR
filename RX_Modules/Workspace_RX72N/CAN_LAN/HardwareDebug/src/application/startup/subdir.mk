################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../src/application/startup/freertos_helper.c \
../src/application/startup/freertos_user_port.c 

COMPILER_OBJS += \
src/application/startup/freertos_helper.obj \
src/application/startup/freertos_user_port.obj 

C_DEPS += \
src/application/startup/freertos_helper.d \
src/application/startup/freertos_user_port.d 

# Each subdirectory must supply rules for building sources it contributes
src/application/startup/%.obj: ../src/application/startup/%.c src/application/startup/Compiler.sub
	@echo 'Scanning and building file: $<'
	ccrx -subcommand="src\application\startup\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	ccrx -subcommand="src\application\startup\cSubCommand.tmp" "$<"


