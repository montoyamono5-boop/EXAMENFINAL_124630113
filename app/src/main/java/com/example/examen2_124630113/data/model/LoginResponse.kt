package com.example.examen2_124630113.data.model

import com.google.gson.annotations.SerializedName

data class LoginResponse(
    @SerializedName("token") val token: String,
    @SerializedName("tipoToken") val tipoToken: String? = null,
    @SerializedName("expiraEn") val expiraEn: String? = null,
    @SerializedName("usuario") val usuario: String? = null
)
