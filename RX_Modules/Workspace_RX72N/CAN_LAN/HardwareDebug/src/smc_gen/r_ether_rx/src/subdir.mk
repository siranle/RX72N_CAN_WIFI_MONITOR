################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../src/smc_gen/r_ether_rx/src/r_ether_rx.c 

COMPILER_OBJS += \
src/smc_gen/r_ether_rx/src/r_ether_rx.obj 

C_DEPS += \
src/smc_gen/r_ether_rx/src/r_ether_rx.d 

# Each subdirectory must supply rules for building sources it contributes
src/smc_gen/r_ether_rx/src/%.obj: ../src/smc_gen/r_ether_rx/src/%.c 
	@echo 'Scanning and building file: $<'
	ccrx -subcommand="src\smc_gen\r_ether_rx\src\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	ccrx -subcommand="src\smc_gen\r_ether_rx\src\cSubCommand.tmp" "$<"


