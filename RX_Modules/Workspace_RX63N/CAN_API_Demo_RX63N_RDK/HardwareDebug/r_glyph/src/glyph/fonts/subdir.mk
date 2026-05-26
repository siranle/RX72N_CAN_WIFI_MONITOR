################################################################################
# Automatically-generated file. Do not edit!
################################################################################

# Add inputs and outputs from these tool invocations to the build variables
C_SRCS += \
../r_glyph/src/glyph/fonts/bitmap_font.c \
../r_glyph/src/glyph/fonts/font_8x16.c \
../r_glyph/src/glyph/fonts/font_8x8.c \
../r_glyph/src/glyph/fonts/font_helvr10.c \
../r_glyph/src/glyph/fonts/font_winfreesystem14x16.c \
../r_glyph/src/glyph/fonts/font_x5x7.c \
../r_glyph/src/glyph/fonts/font_x6x13.c 

COMPILER_OBJS += \
r_glyph/src/glyph/fonts/bitmap_font.obj \
r_glyph/src/glyph/fonts/font_8x16.obj \
r_glyph/src/glyph/fonts/font_8x8.obj \
r_glyph/src/glyph/fonts/font_helvr10.obj \
r_glyph/src/glyph/fonts/font_winfreesystem14x16.obj \
r_glyph/src/glyph/fonts/font_x5x7.obj \
r_glyph/src/glyph/fonts/font_x6x13.obj 

C_DEPS += \
r_glyph/src/glyph/fonts/bitmap_font.d \
r_glyph/src/glyph/fonts/font_8x16.d \
r_glyph/src/glyph/fonts/font_8x8.d \
r_glyph/src/glyph/fonts/font_helvr10.d \
r_glyph/src/glyph/fonts/font_winfreesystem14x16.d \
r_glyph/src/glyph/fonts/font_x5x7.d \
r_glyph/src/glyph/fonts/font_x6x13.d 

# Each subdirectory must supply rules for building sources it contributes
r_glyph/src/glyph/fonts/%.obj: ../r_glyph/src/glyph/fonts/%.c r_glyph/src/glyph/fonts/Compiler.sub
	@echo 'Scanning and building file: $<'
	@echo r_glyph\src\glyph\fonts\cDepSubCommand.tmp=
	@sed -e "s/^/ /" "r_glyph\src\glyph\fonts\cDepSubCommand.tmp"
	ccrx -subcommand="r_glyph\src\glyph\fonts\cDepSubCommand.tmp" -output=dep="$(@:%.obj=%.d)" -MT="$(@:%.d=%.obj)" -MT="$(@:%.obj=%.d)" "$<"
	@echo r_glyph\src\glyph\fonts\cSubCommand.tmp=
	@sed -e "s/^/ /" "r_glyph\src\glyph\fonts\cSubCommand.tmp"
	ccrx -subcommand="r_glyph\src\glyph\fonts\cSubCommand.tmp" "$<"


