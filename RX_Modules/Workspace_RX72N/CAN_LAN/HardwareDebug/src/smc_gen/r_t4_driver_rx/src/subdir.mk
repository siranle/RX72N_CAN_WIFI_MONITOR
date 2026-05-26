################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../src/smc_gen/r_t4_driver_rx/src/ether_callback.c \
../src/smc_gen/r_t4_driver_rx/src/t4_driver.c \
../src/smc_gen/r_t4_driver_rx/src/timer.c 

COMPILER_OBJS += \
src/smc_gen/r_t4_driver_rx/src/ether_callback.obj \
src/smc_gen/r_t4_driver_rx/src/t4_driver.obj \
src/smc_gen/r_t4_driver_rx/src/timer.obj 

C_DEPS += \
src/smc_gen/r_t4_driver_rx/src/ether_callback.d \
src/smc_gen/r_t4_driver_rx/src/t4_driver.d \
src/smc_gen/r_t4_driver_rx/src/timer.d 

# Each subdirectory must supply rules for building sources it contributes
src/smc_gen/r_t4_driver_rx/src/%.obj: ../src/smc_gen/r_t4_driver_rx/src/%.c 
	@echo 'Scanning and building file: $<'
	ccrx -subcommand="src\smc_gen\r_t4_driver_rx\src\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	ccrx -subcommand="src\smc_gen\r_t4_driver_rx\src\cSubCommand.tmp" "$<"


