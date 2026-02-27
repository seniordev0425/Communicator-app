import { useState } from "react";

/**
 * Renders registration/login form and forwards submit actions to parent handlers.
 */
export default function AuthForm({ onRegister, onLogin, status }) {
  const [username, setUsername] = useState("");
  const [password, setPassword] = useState("");

  // Submits the registration form with current credentials.
  const register = async (event) => {
    event.preventDefault();
    await onRegister(username, password);
  };

  // Submits the login form with current credentials.
  const login = async (event) => {
    event.preventDefault();
    await onLogin(username, password);
  };

  return (
    <main className="centered">
      <section className="card">
        <h1>Communicator</h1>
        <p>Register, then log in.</p>
        <form onSubmit={register}>
          <input
            value={username}
            onChange={(event) => setUsername(event.target.value)}
            placeholder="Username"
            required
          />
          <input
            type="password"
            value={password}
            onChange={(event) => setPassword(event.target.value)}
            placeholder="Password"
            required
          />
          <button type="submit">Register</button>
        </form>
        <form onSubmit={login}>
          <button type="submit">Login</button>
        </form>
        {status && <p className="status">{status}</p>}
      </section>
    </main>
  );
}
