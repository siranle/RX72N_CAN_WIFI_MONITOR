################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../src/smc_gen/r_sci_rx/src/targets/rx72n/r_sci_rx72n.c \
../src/smc_gen/r_sci_rx/src/targets/rx72n/r_sci_rx72n_data.c 

COMPILER_OBJS += \
src/smc_gen/r_sci_rx/src/targets/rx72n/r_sci_rx72n.obj \
src/smc_gen/r_sci_rx/src/targets/rx72n/r_sci_rx72n_data.obj 

C_DEPS += \
src/smc_gen/r_sci_rx/src/targets/rx72n/r_sci_rx72n.d \
src/smc_gen/r_sci_rx/src/targets/rx72n/r_sci_rx72n_data.d 

# Each subdirectory must supply rules for building sources it contributes
src/smc_gen/r_sci_rx/src/targets/rx72n/%.obj: ../src/smc_gen/r_sci_rx/src/targets/rx72n/%.c src/smc_gen/r_sci_rx/src/targets/rx72n/Compiler.sub
	@echo 'Scanning and building file: $<'
	ccrx -subcommand="src\smc_gen\r_sci_rx\src\targets\rx72n\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	ccrx -subcommand="src\smc_gen\r_sci_rx\src\targets\rx72n\cSubCommand.tmp" "$<"


