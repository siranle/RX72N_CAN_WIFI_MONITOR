################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../r_rspi_rx600/src/r_rspi_rx600.c 

COMPILER_OBJS += \
r_rspi_rx600/src/r_rspi_rx600.obj 

C_DEPS += \
r_rspi_rx600/src/r_rspi_rx600.d 

# Each subdirectory must supply rules for building sources it contributes
r_rspi_rx600/src/%.obj: ../r_rspi_rx600/src/%.c r_rspi_rx600/src/Compiler.sub
	@echo 'Scanning and building file: $<'
	@echo r_rspi_rx600\src\cDepSubCommand.tmp=
	@sed -e "s/^/ /" "r_rspi_rx600\src\cDepSubCommand.tmp"
	ccrx -subcommand="r_rspi_rx600\src\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	@echo r_rspi_rx600\src\cSubCommand.tmp=
	@sed -e "s/^/ /" "r_rspi_rx600\src\cSubCommand.tmp"
	ccrx -subcommand="r_rspi_rx600\src\cSubCommand.tmp" "$<"


