package com.example.examen2_124630113.ui.viewmodel

import androidx.lifecycle.ViewModel
import androidx.lifecycle.ViewModelProvider
import com.example.examen2_124630113.data.repository.AuthRepository
import com.example.examen2_124630113.data.repository.IncidenciaRepository

class ViewModelFactory(
    private val authRepository: AuthRepository,
    private val incidenciaRepository: IncidenciaRepository? = null
) : ViewModelProvider.Factory {

    @Suppress("UNCHECKED_CAST")
    override fun <T : ViewModel> create(modelClass: Class<T>): T {
        if (modelClass.isAssignableFrom(LoginViewModel::class.java)) {
            return LoginViewModel(authRepository) as T
        }
        if (modelClass.isAssignableFrom(IncidenciaViewModel::class.java) && incidenciaRepository != null) {
            return IncidenciaViewModel(incidenciaRepository, authRepository) as T
        }
        throw IllegalArgumentException("Unknown ViewModel class: ${modelClass.name}")
    }
}
