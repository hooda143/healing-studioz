import 'package:dio/dio.dart';
import 'package:flutter/foundation.dart';
import 'package:flutter_secure_storage/flutter_secure_storage.dart';
import 'api_config.dart';

class ApiClient {
  ApiClient._();

  static final FlutterSecureStorage _storage = const FlutterSecureStorage();

  static final Dio dio = Dio(
    BaseOptions(
      baseUrl: ApiConfig.baseUrl,
      connectTimeout: const Duration(seconds: 20),
      receiveTimeout: const Duration(seconds: 20),
      headers: const {
        "Content-Type": "application/json",
        "Accept": "application/json",
      },
      // Lets you read server error bodies in res.data instead of Dio throwing
      validateStatus: (status) => status != null && status >= 200 && status < 600,
    ),
  )
    ..interceptors.add(
      QueuedInterceptorsWrapper(
        onRequest: (options, handler) async {
          final token = await _storage.read(key: "api_token");
          final hasToken = token != null && token.isNotEmpty;

          if (hasToken) {
            options.headers["Authorization"] = "Bearer $token";
          }

          // ✅ Debug proof: is token being attached + which URL is called
          if (kDebugMode) {
            final fullUrl = "${options.baseUrl}${options.path}";
            debugPrint("➡️ [API] ${options.method} $fullUrl");
            debugPrint("➡️ [API] tokenAttached=$hasToken tokenLen=${token?.length ?? 0}");
          }

          handler.next(options);
        },

        onResponse: (response, handler) async {
          if (kDebugMode) {
            debugPrint("⬅️ [API] ${response.statusCode} ${response.requestOptions.path}");
          }

          // ⚠️ Dev-friendly: DO NOT auto-delete tokens on 401 by default.
          // It can log you out even for a single endpoint auth mismatch.
          // If you want forced logout behavior later, turn this ON.
          //
          // if (response.statusCode == 401) {
          //   await _storage.delete(key: "api_token");
          //   await _storage.delete(key: "api_userId");
          //   await _storage.delete(key: "api_mobile");
          //   await _storage.delete(key: "api_isNewUser");
          // }

          handler.next(response);
        },

        onError: (e, handler) {
          if (kDebugMode) {
            debugPrint("❌ [API] ERROR ${e.type} ${e.message}");
          }
          handler.next(e);
        },
      ),
    )
    ..interceptors.add(
      LogInterceptor(
        request: kDebugMode,
        requestHeader: kDebugMode,
        requestBody: kDebugMode,
        responseHeader: kDebugMode,
        responseBody: kDebugMode,
        error: kDebugMode,
      ),
    );
}
