import { useEffect, useState } from 'react';

const API_URL = 'http://localhost:5198/api/habits';

interface Habit {
    id: number;
    title: string;
    description: string | null;
    targetDaysPerWeek: number;
    createdAtUtc: string;
    totalCompletions: number;
    isCompletedToday: boolean;
}

export default function App() {
    const [habits, setHabits] = useState<Habit[]>([]);
    const [title, setTitle] = useState('');
    const [description, setDescription] = useState('');
    const [targetDaysPerWeek, setTargetDaysPerWeek] = useState(5);
    const [message, setMessage] = useState<string | null>(null);
    const [loading, setLoading] = useState(true);

    async function loadHabits() {
        const res = await fetch(API_URL);
        if (!res.ok) throw new Error('Alışkanlıklar yüklenemedi.');
        const data: Habit[] = await res.json();
        setHabits(data);
    }

    useEffect(() => {
        let cancelled = false;

        fetch(API_URL)
            .then((res) => {
                if (!res.ok) throw new Error('Alışkanlıklar yüklenemedi.');
                return res.json() as Promise<Habit[]>;
            })
            .then((data) => {
                if (!cancelled) setHabits(data);
            })
            .catch((err) => {
                if (!cancelled) {
                    setMessage(err instanceof Error ? err.message : 'Bağlantı hatası.');
                }
            })
            .finally(() => {
                if (!cancelled) setLoading(false);
            });

        return () => {
            cancelled = true;
        };
    }, []);

    async function handleCreate(e: React.FormEvent) {
        e.preventDefault();
        setMessage(null);

        const res = await fetch(API_URL, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({
                title,
                description: description.trim() || null,
                targetDaysPerWeek,
            }),
        });

        if (!res.ok) {
            const problem = await res.json().catch(() => null);
            const firstError = problem?.errors
                ? (Object.values(problem.errors).flat()[0] as string)
                : 'Kayıt eklenemedi.';
            setMessage(firstError);
            return;
        }

        setTitle('');
        setDescription('');
        setTargetDaysPerWeek(5);
        await loadHabits();
    }

    async function handleComplete(id: number) {
        setMessage(null);
        const res = await fetch(`${API_URL}/${id}/completions`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({}),
        });

        if (res.status === 409) {
            setMessage('Bu alışkanlık bugün zaten tamamlandı.');
            return;
        }

        if (!res.ok) {
            setMessage('Tamamlama kaydedilemedi.');
            return;
        }

        await loadHabits();
    }

    async function handleDelete(id: number) {
        setMessage(null);
        const res = await fetch(`${API_URL}/${id}`, { method: 'DELETE' });
        if (res.ok) {
            await loadHabits();
        }
    }

    return (
        <main className="container">
            <h1>Habit Tracker</h1>

            <form className="habit-form" onSubmit={handleCreate}>
                <input
                    type="text"
                    placeholder="Alışkanlık adı (ör. Su İç)"
                    value={title}
                    onChange={(e) => setTitle(e.target.value)}
                />
                <input
                    type="text"
                    placeholder="Açıklama (opsiyonel)"
                    value={description}
                    onChange={(e) => setDescription(e.target.value)}
                />
                <label>
                    Haftalık hedef (gün):
                    <input
                        type="number"
                        min={1}
                        max={7}
                        value={targetDaysPerWeek}
                        onChange={(e) => setTargetDaysPerWeek(Number(e.target.value))}
                    />
                </label>
                <button type="submit">Ekle</button>
            </form>

            {message && <p className="alert">{message}</p>}

            {loading ? (
                <p>Yükleniyor...</p>
            ) : habits.length === 0 ? (
                <p>Henüz alışkanlık yok.</p>
            ) : (
                <ul className="habit-list">
                    {habits.map((h) => (
                        <li key={h.id} className="habit-card">
                            <div>
                                <strong>{h.title}</strong>
                                {h.description && <p className="desc">{h.description}</p>}
                                <small>
                                    Hedef: {h.targetDaysPerWeek} gün/hafta · Toplam: {h.totalCompletions} kez
                                </small>
                            </div>
                            <div className="actions">
                                <button
                                    className={h.isCompletedToday ? 'done' : ''}
                                    disabled={h.isCompletedToday}
                                    onClick={() => handleComplete(h.id)}
                                >
                                    {h.isCompletedToday ? 'Tamamlandı ✓' : 'Bugün Yaptım'}
                                </button>
                                <button className="danger" onClick={() => handleDelete(h.id)}>
                                    Sil
                                </button>
                            </div>
                        </li>
                    ))}
                </ul>
            )}
        </main>
    );
}