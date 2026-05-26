################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../r_glyph/src/glyph/glyph.c 

COMPILER_OBJS += \
r_glyph/src/glyph/glyph.obj 

C_DEPS += \
r_glyph/src/glyph/glyph.d 

# Each subdirectory must supply rules for building sources it contributes
r_glyph/src/glyph/%.obj: ../r_glyph/src/glyph/%.c r_glyph/src/glyph/Compiler.sub
	@echo 'Scanning and building file: $<'
	@echo r_glyph\src\glyph\cDepSubCommand.tmp=
	@sed -e "s/^/ /" "r_glyph\src\glyph\cDepSubCommand.tmp"
	ccrx -subcommand="r_glyph\src\glyph\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	@echo r_glyph\src\glyph\cSubCommand.tmp=
	@sed -e "s/^/ /" "r_glyph\src\glyph\cSubCommand.tmp"
	ccrx -subcommand="r_glyph\src\glyph\cSubCommand.tmp" "$<"


