package com.example.examen2_124630113.ui.activity

import android.content.Intent
import android.os.Bundle
import android.view.View
import android.widget.Toast
import androidx.activity.viewModels
import androidx.appcompat.app.AppCompatActivity
import com.example.examen2_124630113.R
import com.example.examen2_124630113.data.local.TokenManager
import com.example.examen2_124630113.data.model.Resource
import com.example.examen2_124630113.data.network.RetrofitClient
import com.example.examen2_124630113.data.repository.AuthRepository
import com.example.examen2_124630113.databinding.ActivityLoginBinding
import com.example.examen2_124630113.ui.viewmodel.LoginViewModel
import com.example.examen2_124630113.ui.viewmodel.ViewModelFactory

class LoginActivity : AppCompatActivity() {

    private lateinit var binding: ActivityLoginBinding
    private lateinit var tokenManager: TokenManager

    private val viewModel: LoginViewModel by viewModels {
        tokenManager = TokenManager(this)
        val apiService = RetrofitClient.getApiService(tokenManager)
        val authRepo = AuthRepository(apiService, tokenManager)
        ViewModelFactory(authRepo)
    }

    override fun onCreate(savedInstanceState: Bundle?) {
        super.onCreate(savedInstanceState)

        tokenManager = TokenManager(this)
        if (tokenManager.isLoggedIn()) {
            startMainActivity()
            return
        }

        // Si había un token pero ya expiró, se borra y se avisa al usuario.
        var aviso = intent.getStringExtra(EXTRA_MENSAJE)
        if (tokenManager.tokenExpirado()) {
            tokenManager.clearToken()
            aviso = aviso ?: "Tu sesión ha expirado. Inicia sesión de nuevo."
        }

        binding = ActivityLoginBinding.inflate(layoutInflater)
        setContentView(binding.root)

        // Mensaje de sesión inválida / expirada / cerrada.
        aviso?.let { Toast.makeText(this, it, Toast.LENGTH_LONG).show() }

        setupListeners()
        observeViewModel()
    }

    private fun setupListeners() {
        binding.btnLogin.setOnClickListener {
            val usuario = binding.etUsuario.text.toString().trim()
            val contrasena = binding.etContrasena.text.toString().trim()

            var hasError = false
            if (usuario.isEmpty()) {
                binding.tilUsuario.error = "Ingrese su usuario"
                hasError = true
            } else {
                binding.tilUsuario.error = null
            }

            if (contrasena.isEmpty()) {
                binding.tilContrasena.error = "Ingrese su contraseña"
                hasError = true
            } else {
                binding.tilContrasena.error = null
            }

            if (!hasError) {
                viewModel.login(usuario, contrasena)
            }
        }

        binding.tvOlvidaste.setOnClickListener {
            Toast.makeText(this, "Para recuperar su contraseña, contacte al administrador del sistema.", Toast.LENGTH_LONG).show()
        }

        binding.tvContactaSoporte.setOnClickListener {
            Toast.makeText(this, "Canal de soporte disponible 24/7 en soporte@incidencias.com", Toast.LENGTH_LONG).show()
        }
    }

    private fun observeViewModel() {
        viewModel.loginState.observe(this) { resource ->
            when (resource) {
                is Resource.Loading -> {
                    binding.progressBar.visibility = View.VISIBLE
                    binding.btnLogin.isEnabled = false
                    binding.btnLogin.text = getString(R.string.iniciando_sesion)
                }
                is Resource.Success -> {
                    binding.progressBar.visibility = View.GONE
                    binding.btnLogin.isEnabled = true
                    binding.btnLogin.text = getString(R.string.btn_ingresar)
                    if (!resource.data?.token.isNullOrBlank()) {
                        Toast.makeText(this, "Bienvenido ${resource.data?.usuario ?: ""}", Toast.LENGTH_SHORT).show()
                        startMainActivity()
                    }
                }
                is Resource.Error -> {
                    binding.progressBar.visibility = View.GONE
                    binding.btnLogin.isEnabled = true
                    binding.btnLogin.text = getString(R.string.btn_ingresar)
                    Toast.makeText(this, resource.message ?: "Error de inicio de sesión", Toast.LENGTH_LONG).show()
                }
            }
        }
    }

    companion object {
        const val EXTRA_MENSAJE = "extra_mensaje"
    }

    private fun startMainActivity() {
        val intent = Intent(this, MainActivity::class.java)
        startActivity(intent)
        finish()
    }
}
