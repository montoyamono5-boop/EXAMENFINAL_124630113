package com.example.examen2_124630113.ui.viewmodel

import androidx.lifecycle.LiveData
import androidx.lifecycle.MutableLiveData
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.examen2_124630113.data.model.LoginResponse
import com.example.examen2_124630113.data.model.Resource
import com.example.examen2_124630113.data.repository.AuthRepository
import kotlinx.coroutines.launch

class LoginViewModel(private val authRepository: AuthRepository) : ViewModel() {

    private val _loginState = MutableLiveData<Resource<LoginResponse>>()
    val loginState: LiveData<Resource<LoginResponse>> get() = _loginState

    fun login(usuario: String, contrasena: String) {
        if (usuario.isBlank() || contrasena.isBlank()) {
            _loginState.value = Resource.Error("Por favor ingrese usuario y contraseña")
            return
        }

        _loginState.value = Resource.Loading()
        viewModelScope.launch {
            val result = authRepository.login(usuario, contrasena)
            _loginState.value = result
        }
    }

    fun isLoggedIn(): Boolean {
        return authRepository.isLoggedIn()
    }

    fun resetState() {
        _loginState.value = Resource.Success(LoginResponse("", null, null))
    }
}
