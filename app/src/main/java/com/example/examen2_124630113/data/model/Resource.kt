package com.example.examen2_124630113.data.model

sealed class Resource<T>(
    val data: T? = null,
    val message: String? = null,
    val isUnauthorized: Boolean = false
) {
    class Success<T>(data: T) : Resource<T>(data)
    class Error<T>(message: String, data: T? = null, isUnauthorized: Boolean = false) :
        Resource<T>(data, message, isUnauthorized)
    class Loading<T>(data: T? = null) : Resource<T>(data)
}
