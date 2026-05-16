import { useState, useEffect } from "react";
import { registerLpr, getAllLprs } from "../api/api";
import "../styles/lpr.css";

const LprRegistrationPage = () => {
  const [name, setName] = useState("");
  const [range, setRange] = useState(1);
  const [message, setMessage] = useState("");
   const [lprs, setLprs] = useState<any[]>([]);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    try {
      await registerLpr({
        name,
        range,
      });

      setMessage("LPR successfully registered");
      setName("");
      setRange(1);
      loadLprs();
    } catch {
      setMessage("Registration failed");
    }
  };

  const loadLprs = async () => {
    const response = await getAllLprs();
    setLprs(response.data);
  };

  useEffect(() => {
    loadLprs();
  }, []);

  return (
    <div className="lpr-container">
      <div className="lpr-content">
        <form className="lpr-form" onSubmit={handleSubmit}>
          <h2>Register Decision Maker</h2>

          <label>Name</label>
          <input
            type="text"
            value={name}
            onChange={(e) => setName(e.target.value)}
            required
          />

          <label>Competence Level (Range)</label>
          <input
            type="number"
            min={1}
            max={10}
            value={range}
            onChange={(e) => setRange(Number(e.target.value))}
            required
          />

          <button type="submit">Register</button>

          {message && <p>{message}</p>}
        </form>

        <div className="lpr-list">
          <h2>Registered LPRs</h2>

          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Range</th>
              </tr>
            </thead>

            <tbody>
              {lprs.map((item) => (
                <tr key={item.id}>
                  <td>{item.name}</td>
                  <td>{item.range}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </div>
    </div>
  );
};

export default LprRegistrationPage;
