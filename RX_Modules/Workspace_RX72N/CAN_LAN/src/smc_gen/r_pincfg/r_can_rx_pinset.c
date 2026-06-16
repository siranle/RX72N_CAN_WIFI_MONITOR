/*
* Copyright (c) 2016 - 2025 Renesas Electronics Corporation and/or its affiliates
*
* SPDX-License-Identifier: BSD-3-Clause
*/

/***********************************************************************************************************************
* File Name    : r_can_rx_pinset.c
* Version      : 1.0.2
* Device(s)    : R5F572NNHxFB
* Tool-Chain   : RXC toolchain
* Description  : Setting of port and mpc registers
***********************************************************************************************************************/

/***********************************************************************************************************************
Includes
***********************************************************************************************************************/
#include "r_can_rx_pinset.h"
#include "platform.h"

/***********************************************************************************************************************
Global variables and functions
***********************************************************************************************************************/

/***********************************************************************************************************************
* Function Name: R_CAN_PinSet_CAN1
* Description  : This function initializes pins for r_can_rx module
* Arguments    : none
* Return Value : none
***********************************************************************************************************************/
void R_CAN_PinSet_CAN1()
{
    R_BSP_RegisterProtectDisable(BSP_REG_PROTECT_MPC);

    /* Set CRX1 pin */
    PORT5.PMR.BIT.B5 = 0U;
    PORT5.PDR.BIT.B5 = 0U;
    MPC.P55PFS.BYTE = 0x10U;
    PORT5.PMR.BIT.B5 = 1U;
    PORT5.PDR.BIT.B5 = 0U;

    /* Set CTX1 pin */
    PORT5.PMR.BIT.B4 = 0U;
    PORT5.PDR.BIT.B4 = 0U;
    MPC.P54PFS.BYTE = 0x10U;
    PORT5.PMR.BIT.B4 = 1U;
    PORT5.PDR.BIT.B4 = 1U;

    R_BSP_RegisterProtectEnable(BSP_REG_PROTECT_MPC);
}

