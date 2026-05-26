################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../src/smc_gen/r_ether_rx/src/targets/rx72n/r_ether_setting_rx72n.c 

COMPILER_OBJS += \
src/smc_gen/r_ether_rx/src/targets/rx72n/r_ether_setting_rx72n.obj 

C_DEPS += \
src/smc_gen/r_ether_rx/src/targets/rx72n/r_ether_setting_rx72n.d 

# Each subdirectory must supply rules for building sources it contributes
src/smc_gen/r_ether_rx/src/targets/rx72n/%.obj: ../src/smc_gen/r_ether_rx/src/targets/rx72n/%.c 
	@echo 'Scanning and building file: $<'
	ccrx -subcommand="src\smc_gen\r_ether_rx\src\targets\rx72n\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	ccrx -subcommand="src\smc_gen\r_ether_rx\src\targets\rx72n\cSubCommand.tmp" "$<"


