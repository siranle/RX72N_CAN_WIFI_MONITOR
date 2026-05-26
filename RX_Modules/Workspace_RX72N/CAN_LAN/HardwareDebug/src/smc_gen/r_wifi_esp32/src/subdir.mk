################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_api.c \
../src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_queue.c \
../src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_recv_task.c 

COMPILER_OBJS += \
src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_api.obj \
src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_queue.obj \
src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_recv_task.obj 

C_DEPS += \
src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_api.d \
src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_queue.d \
src/smc_gen/r_wifi_esp32/src/r_wifi_esp32_recv_task.d 

# Each subdirectory must supply rules for building sources it contributes
src/smc_gen/r_wifi_esp32/src/%.obj: ../src/smc_gen/r_wifi_esp32/src/%.c src/smc_gen/r_wifi_esp32/src/Compiler.sub
	@echo 'Scanning and building file: $<'
	ccrx -subcommand="src\smc_gen\r_wifi_esp32\src\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	ccrx -subcommand="src\smc_gen\r_wifi_esp32\src\cSubCommand.tmp" "$<"


